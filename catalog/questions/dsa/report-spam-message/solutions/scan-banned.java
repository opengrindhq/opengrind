class Solution {
    public boolean reportSpam(String[] message, String[] bannedWords) {
        int hits = 0;
        for (String word : message) {
            for (String banned : bannedWords) {
                if (word.equals(banned)) {
                    hits++;
                    break;
                }
            }
            if (hits == 2) {
                return true;
            }
        }
        return false;
    }
}
