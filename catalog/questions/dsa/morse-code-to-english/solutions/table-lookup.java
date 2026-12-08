class Solution {
    public String morseToEnglish(String code) {
        String alphabet = "abcdefghijklmnopqrstuvwxyz0123456789";
        String[] codes = {".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..", "-----", ".----", "..---", "...--", "....-", ".....", "-....", "--...", "---..", "----."};
        Map<String, Character> table = new HashMap<>();
        for (int i = 0; i < codes.length; i++) table.put(codes[i], alphabet.charAt(i));
        StringBuilder out = new StringBuilder();
        for (String group : code.trim().split(" +")) out.append(table.get(group));
        return out.toString();
    }
}
