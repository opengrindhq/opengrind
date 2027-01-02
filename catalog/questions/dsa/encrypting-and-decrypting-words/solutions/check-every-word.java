class Encrypter {
    private final Map<Character, String> codeOf = new HashMap<>();
    private final String[] dictionary;

    public Encrypter(char[] keys, String[] values, String[] dictionary) {
        for (int i = 0; i < keys.length; i++) codeOf.put(keys[i], values[i]);
        this.dictionary = dictionary;
    }

    public String encrypt(String word1) {
        StringBuilder sb = new StringBuilder();
        for (char ch : word1.toCharArray()) {
            String code = codeOf.get(ch);
            if (code == null) return "";
            sb.append(code);
        }
        return sb.toString();
    }

    public int decrypt(String word2) {
        int count = 0;
        for (String word : dictionary) {
            // The code is empty when a letter of the word is not a key, so it never equals word2.
            String code = encrypt(word);
            if (code.equals(word2)) count++;
        }
        return count;
    }
}
