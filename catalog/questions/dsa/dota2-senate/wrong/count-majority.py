def predict_party_victory(senate):
    return "Radiant" if senate.count("R") >= senate.count("D") else "Dire"
