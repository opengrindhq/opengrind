import java.util.*;

class MagicDictionary {
    private Set<String> words = new HashSet<>();

    public MagicDictionary() {
    }

    public void buildDict(String[] dictionary) {
        words = new HashSet<>(Arrays.asList(dictionary));
    }

    public boolean search(String searchWord) {
        String alphabet = "abcdefghijklmnopqrstuvwxyz";
        for (int i = 0; i < searchWord.length(); i++) {
            int own = searchWord.charAt(i) - 'a';
            for (int change = 0; change < 26; change++) {
                if (change == own) {
                    continue;
                }
                String candidate = searchWord.substring(0, i) + alphabet.charAt(change) + searchWord.substring(i + 1);
                if (words.contains(candidate)) {
                    return true;
                }
            }
        }
        return false;
    }
}
