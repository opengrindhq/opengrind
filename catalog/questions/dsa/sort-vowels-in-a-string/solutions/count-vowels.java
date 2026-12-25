class Solution {
    public String sortVowels(String s) {
        String order = "AEIOUaeiou";  // in code order: uppercase letters come before lowercase ones
        int[] counts = new int[128];
        for (char ch : s.toCharArray()) {
            if (order.indexOf(ch) >= 0) counts[ch]++;
        }
        // Each vowel, in code order, repeated as many times as it appeared.
        StringBuilder pool = new StringBuilder();
        for (char v : order.toCharArray()) {
            for (int i = 0; i < counts[v]; i++) pool.append(v);
        }
        int taken = 0;
        StringBuilder out = new StringBuilder();
        for (char ch : s.toCharArray()) {
            char put = ch;  // a consonant stays where it is
            if (order.indexOf(ch) >= 0) put = pool.charAt(taken++);
            out.append(put);
        }
        return out.toString();
    }
}
