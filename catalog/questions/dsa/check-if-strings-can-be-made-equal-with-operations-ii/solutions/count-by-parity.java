class Solution {
    public boolean checkStrings(String s1, String s2) {
        int[][] balance = new int[2][26];
        for (int i = 0; i < s1.length(); i++) {
            balance[i % 2][s1.charAt(i) - 'a']++;
            balance[i % 2][s2.charAt(i) - 'a']--;
        }
        for (int[] group : balance)
            for (int count : group)
                if (count != 0) return false;
        return true;
    }
}
