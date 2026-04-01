import requests
import pandas as pd

def get_crypto_data():
    try:
        url = "https://api.coingecko.com/api/v3/coins/markets?vs_currency=usd"
        response = requests.get(url, timeout=5)

        print("STATUS:", response.status_code)

        data = response.json()
        print("DATA:", data)

        # Handle API error
        if not isinstance(data, list):
            print("Invalid API response")
            return []

        df = pd.DataFrame(data)

        required_cols = ["name", "current_price", "market_cap"]
        available_cols = [col for col in required_cols if col in df.columns]

        if not available_cols:
            print("Missing columns")
            return []

        df = df[available_cols].head(10)

        return df.to_dict(orient="records")

    except Exception as e:
        print("ERROR:", str(e))
        return []