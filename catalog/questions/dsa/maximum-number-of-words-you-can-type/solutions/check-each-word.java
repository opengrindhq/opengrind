class Solution {
    public int canBeTypedWords(String text, String brokenLetters) {
        boolean[] broken = new boolean[26];
        for (char key : brokenLetters.toCharArray()) {
            broken[key - 'a'] = true;
        }
        int typed = 0;
        String[] words = text.split(" ");
        for (String word : words) {
            boolean canType = true;
            for (char letter : word.toCharArray()) {
                if (broken[letter - 'a']) {
                    canType = false;
                    break;
                }
            }
            if (canType) typed++;
        }
        return typed;
    }
}
