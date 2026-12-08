class Solution {
    public String generateTheString(int n) {
        StringBuilder sb = new StringBuilder();
        int run = (n % 2 == 1) ? n : n - 1;
        for (int i = 0; i < run; i++) {
            sb.append('a');
        }
        if (n % 2 == 0) {
            sb.append('b');
        }
        return sb.toString();
    }
}
