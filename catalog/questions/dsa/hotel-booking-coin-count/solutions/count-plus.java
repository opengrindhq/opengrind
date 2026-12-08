class Solution {
    public int countCoins(String[] queries) {
        int count = 0;
        for (String q : queries) {
            if (q.charAt(0) == '+') count++;
        }
        return count;
    }
}
