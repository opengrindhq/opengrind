class Solution {
    public String shiftString(String s, int[][] shifts) {
        int n = s.length();
        long net = 0;
        for (int[] op : shifts) net += op[0] == 1 ? op[1] : -op[1];
        int k = (int) (((net % n) + n) % n);
        return s.substring(n - k) + s.substring(0, n - k);
    }
}
