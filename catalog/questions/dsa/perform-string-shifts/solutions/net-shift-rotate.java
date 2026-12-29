class Solution {
    public String shiftString(String s, int[][] shifts) {
        int n = s.length();
        long net = 0; // right moves add, left moves take away
        for (int[] op : shifts) {
            int direction = op[0], amount = op[1];
            if (direction == 1) {
                net += amount;
            } else {
                net -= amount;
            }
        }
        int k = (int) (((net % n) + n) % n); // % keeps the minus sign, so add n and reduce again
        int cut = n - k;
        String rotated = s.substring(cut) + s.substring(0, cut);
        return rotated;
    }
}
