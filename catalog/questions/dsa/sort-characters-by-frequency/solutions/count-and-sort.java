class Solution {
    public String frequencySort(String s) {
        int[] counts = new int[128];
        for (char c : s.toCharArray()) {
            counts[c]++;
        }
        List<Character> distinct = new ArrayList<>();
        for (char c = 0; c < 128; c++) {
            if (counts[c] > 0) {
                distinct.add(c);
            }
        }
        // Most copies first; each character is written out as one block.
        distinct.sort((a, b) -> counts[b] - counts[a]);
        StringBuilder out = new StringBuilder();
        for (char c : distinct) {
            out.append(String.valueOf(c).repeat(counts[c]));
        }
        return out.toString();
    }
}
