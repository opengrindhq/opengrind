class Solution {
    public boolean canConvert(String a, String b, int k) {
        int[] countA = new int[26];
        int[] countB = new int[26];
        for (char ch : a.toCharArray()) countA[ch - 'a']++;
        for (char ch : b.toCharArray()) countB[ch - 'a']++;
        int raised = 0;
        for (int c = 0; c < 26; c++) {
            int need = countB[c];
            int have = countA[c] + raised;
            if (have < need) return false;
            int surplus = have - need;
            if (c == 25) return surplus == 0;
            if (surplus % k != 0) return false;
            raised = surplus;
        }
        return true;
    }
}
