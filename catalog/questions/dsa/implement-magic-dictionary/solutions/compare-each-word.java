class MagicDictionary {
    private String[] words = new String[0];

    public MagicDictionary() {
    }

    public void buildDict(String[] dictionary) {
        words = dictionary.clone();
    }

    public boolean search(String searchWord) {
        for (String word : words) {
            if (word.length() != searchWord.length()) {
                continue;
            }
            int differences = 0;
            for (int i = 0; i < word.length() && differences <= 1; i++) {
                if (word.charAt(i) != searchWord.charAt(i)) {
                    differences++;
                }
            }
            if (differences == 1) {
                return true;
            }
        }
        return false;
    }
}
