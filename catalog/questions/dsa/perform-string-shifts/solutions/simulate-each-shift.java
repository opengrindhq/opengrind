class Solution {
    public String shiftString(String s, int[][] shifts) {
        int n = s.length();
        for (int[] op : shifts) {
            int direction = op[0], amount = op[1];
            int k = amount % n; // full turns change nothing
            int cut = direction == 1 ? n - k : k;
            s = s.substring(cut) + s.substring(0, cut);
        }
        return s;
    }
}
