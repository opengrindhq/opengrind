class Solution {
    public int canBeTypedWords(String text, String brokenLetters) {
        int typed = 0;
        String[] words = text.split(" ");
        for (String word : words) {
            boolean canType = true;
            for (char letter : word.toCharArray()) {
                for (int k = 0; k < brokenLetters.length(); k++) {
                    char key = brokenLetters.charAt(k);
                    if (key == letter) {
                        canType = false;
                        break;
                    }
                }
                if (!canType) break;
            }
            if (canType) typed++;
        }
        return typed;
    }
}
