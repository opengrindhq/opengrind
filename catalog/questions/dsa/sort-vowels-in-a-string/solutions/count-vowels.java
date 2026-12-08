class Solution {
    public String sortVowels(String s) {
        String order = "AEIOUaeiou";  // in code order: uppercase letters come before lowercase ones
        int[] counts = new int[128];
        for (char ch : s.toCharArray()) {
            if (order.indexOf(ch) >= 0) counts[ch]++;
        }
        StringBuilder sorted = new StringBuilder();
        for (char v : order.toCharArray()) {
            for (int i = 0; i < counts[v]; i++) sorted.append(v);
        }
        char[] result = s.toCharArray();
        int next = 0;
        for (int i = 0; i < result.length; i++) {
            if (order.indexOf(result[i]) >= 0) result[i] = sorted.charAt(next++);
        }
        return new String(result);
    }
}
