class Solution {
    public int uniqueMorseRepresentations(String[] words) {
        String[] morse = {".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---",
                          "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-",
                          "..-", "...-", ".--", "-..-", "-.--", "--.."};
        List<String> codes = new ArrayList<>();
        for (String word : words) {
            StringBuilder built = new StringBuilder();
            for (char ch : word.toCharArray()) {
                String piece = morse[ch - 'a'];
                built.append(piece);
            }
            String code = built.toString();
            int at = 0;
            while (at < codes.size() && !codes.get(at).equals(code)) {
                at++;
            }
            if (at == codes.size()) {
                codes.add(code);
            }
        }
        return codes.size();
    }
}
