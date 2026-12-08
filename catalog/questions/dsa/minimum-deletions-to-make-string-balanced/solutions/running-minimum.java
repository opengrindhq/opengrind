class Solution {
    public int minimumDeletions(String s) {
        int deletions = 0;
        int bSeen = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == 'b') {
                bSeen++;
            } else {
                deletions = Math.min(deletions + 1, bSeen);
            }
        }
        return deletions;
    }
}
