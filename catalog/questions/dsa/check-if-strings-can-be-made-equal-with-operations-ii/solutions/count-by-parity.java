class Solution {
    public boolean checkStrings(String s1, String s2) {
        int[][] balance = new int[2][26];
        for (int i = 0; i < s1.length(); i++) {
            int group = i % 2;
            balance[group][s1.charAt(i) - 'a']++;
            balance[group][s2.charAt(i) - 'a']--;
        }
        for (int[] counts : balance)
            for (int count : counts)
                if (count != 0) return false;
        return true;
    }
}
