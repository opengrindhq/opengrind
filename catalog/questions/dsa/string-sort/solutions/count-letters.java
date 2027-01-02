class Solution {
    public String sortString(String s) {
        int[] counts = new int[26]; // one count for each letter, a to z
        for (char ch : s.toCharArray()) {
            int slot = ch - 'a'; // a is slot 0, z is slot 25
            counts[slot]++;
        }
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < 26; i++) {
            char letter = (char) ('a' + i);
            for (int k = 0; k < counts[i]; k++) out.append(letter);
        }
        return out.toString();
    }
}
