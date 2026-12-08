function morseToEnglish(code) {
    const alphabet = "abcdefghijklmnopqrstuvwxyz0123456789";
    const codes = [".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..", "-----", ".----", "..---", "...--", "....-", ".....", "-....", "--...", "---..", "----."];
    const table = new Map();
    codes.forEach((group, i) => table.set(group, alphabet[i]));
    return code.trim().split(/ +/).map(group => table.get(group)).join("");
}
