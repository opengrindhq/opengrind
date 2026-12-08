class Solution {
    public int maxLength(String[] strings) {
        int best = 0;
        for (String s : strings) {
            best = Math.max(best, s.length());
        }
        return best;
    }
}
