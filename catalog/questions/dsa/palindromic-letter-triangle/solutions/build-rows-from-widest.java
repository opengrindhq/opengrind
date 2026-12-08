class Solution {
    public List<String> palindromicTriangle(int n) {
        String letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        List<String> rows = new ArrayList<>();
        for (int k = 0; k < n; k++) {
            String half = letters.substring(0, n - k);
            String mirror = new StringBuilder(half).reverse().toString();
            rows.add(half + mirror);
        }
        return rows;
    }
}
