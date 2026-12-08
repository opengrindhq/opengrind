class Solution {
    public boolean reportSpam(String[] message, String[] bannedWords) {
        Set<String> banned = new HashSet<>(Arrays.asList(bannedWords));
        int hits = 0;
        for (String word : message) {
            if (banned.contains(word)) {
                hits++;
                if (hits == 2) {
                    return true;
                }
            }
        }
        return false;
    }
}
