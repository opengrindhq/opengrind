class Solution {
    public int longestDecomposition(String text) {
        int count = 0;
        while (!text.isEmpty()) {
            boolean matched = false;
            for (int size = 1; size <= text.length() / 2; size++) {
                if (text.substring(0, size).equals(text.substring(text.length() - size))) {
                    count += 2;
                    text = text.substring(size, text.length() - size);
                    matched = true;
                    break;
                }
            }
            if (!matched) {
                return count + 1;
            }
        }
        return count;
    }
}
