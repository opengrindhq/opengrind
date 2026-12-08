class Solution {
    public boolean[] matchingEnds(String[] words) {
        boolean[] result = new boolean[words.length - 1];
        for (int i = 0; i + 1 < words.length; i++) {
            String a = words[i];
            String b = words[i + 1];
            result[i] = a.charAt(0) == b.charAt(0) && a.charAt(a.length() - 1) == b.charAt(b.length() - 1);
        }
        return result;
    }
}
