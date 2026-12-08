class Encrypter {
    // The code for each key, and how many dictionary words encrypt to each code.
    private final Map<Character, String> codeOf = new HashMap<>();
    private final Map<String, Integer> counts = new HashMap<>();

    public Encrypter(char[] keys, String[] values, String[] dictionary) {
        for (int i = 0; i < keys.length; i++) codeOf.put(keys[i], values[i]);
        for (String word : dictionary) {
            String code = encryptWord(word);
            if (!code.isEmpty()) counts.merge(code, 1, Integer::sum);
        }
    }

    private String encryptWord(String word) {
        StringBuilder sb = new StringBuilder();
        for (char ch : word.toCharArray()) {
            String code = codeOf.get(ch);
            if (code == null) return "";
            sb.append(code);
        }
        return sb.toString();
    }

    public String encrypt(String word1) {
        return encryptWord(word1);
    }

    public int decrypt(String word2) {
        return counts.getOrDefault(word2, 0);
    }
}
