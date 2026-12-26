class Solution {
    public int minDeletionSize(String[] strs) {
        int deleted = 0;
        for (int col = 0; col < strs[0].length(); col++) {
            for (int row = 1; row < strs.length; row++) {
                char above = strs[row - 1].charAt(col);
                char letter = strs[row].charAt(col);
                if (letter < above) {
                    deleted++;
                    break;
                }
            }
        }
        return deleted;
    }
}
