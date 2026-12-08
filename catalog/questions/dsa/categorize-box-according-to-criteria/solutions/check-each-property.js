function categorizeBox(length, width, height, mass) {
    const volume = length * width * height;
    const bulky = Math.max(length, width, height) >= 10000 || volume >= 1e9;
    const heavy = mass >= 100;
    if (bulky && heavy) return "Both";
    if (bulky) return "Bulky";
    if (heavy) return "Heavy";
    return "Neither";
}
