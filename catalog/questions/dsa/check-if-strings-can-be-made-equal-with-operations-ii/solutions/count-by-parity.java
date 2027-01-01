class Solution {
    public boolean checkStrings(String s1, String s2) {
        int[][] balance = new int[2][26];
        for (int i = 0; i < s1.length(); i++) {
            int group = i % 2;
            int add = s1.charAt(i) - 'a';
            int take = s2.charAt(i) - 'a';
            balance[group][add]++;
            balance[group][take]--;
        }
        for (int[] counts : balance)
            for (int count : counts)
                if (count != 0) return false;
        return true;
    }
}
