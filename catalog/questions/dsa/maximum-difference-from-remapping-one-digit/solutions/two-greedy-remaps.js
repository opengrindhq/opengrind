function minMaxDifference(num) {
    const digits = String(num);
    const leading = digits[0];
    let growing = "";  // the first digit below nine, once the loop meets it
    let largest = "", smallest = "";
    for (const digit of digits) {
        if (growing === "" && digit !== "9") growing = digit;
        largest += digit === growing ? "9" : digit;
        smallest += digit === leading ? "0" : digit;
    }
    return Number(largest) - Number(smallest);
}
