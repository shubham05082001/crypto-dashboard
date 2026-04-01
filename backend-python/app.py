from flask import Flask, jsonify
from services.crypto_service import get_crypto_data

app = Flask(__name__)

@app.route("/crypto")
def crypto():
    try:
        data = get_crypto_data()
        return jsonify(data)
    except Exception as e:
        print("API ERROR:", e)
        return jsonify([])

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=5000, debug=True)