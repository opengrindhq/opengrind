class Solution {
    public char nodeGender(long n, long k) {
        StringBuilder row = new StringBuilder("M");
        for (long level = 2; level <= n; level++) {
            StringBuilder built = new StringBuilder();
            for (int i = 0; i < row.length(); i++) {
                char parent = row.charAt(i);
                built.append(parent);  // the left child is the same
                built.append(parent == 'M' ? 'F' : 'M');  // the right child is the opposite
            }
            row = built;
        }
        return row.charAt((int) (k - 1));
    }
}
