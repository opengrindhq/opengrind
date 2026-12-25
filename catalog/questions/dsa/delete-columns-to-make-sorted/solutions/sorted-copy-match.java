import java.util.Arrays;

class Solution {
    public int minDeletionSize(String[] strs) {
        int deleted = 0;
        for (int col = 0; col < strs[0].length(); col++) {
            char[] column = new char[strs.length];
            for (int row = 0; row < strs.length; row++) {
                column[row] = strs[row].charAt(col);
            }
            char[] inOrder = column.clone();
            Arrays.sort(inOrder);
            if (!Arrays.equals(column, inOrder)) {
                deleted++;
            }
        }
        return deleted;
    }
}
