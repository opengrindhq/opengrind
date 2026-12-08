function minMaxDifference(num) {
    const digits = String(num);
    const growing = [...digits].find(ch => ch !== "9");
    const largest = growing === undefined ? num : Number(digits.split(growing).join("9"));
    const smallest = Number(digits.split(digits[0]).join("0"));
    return largest - smallest;
}
