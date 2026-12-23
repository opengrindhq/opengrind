class Solution {
    public String frequencySort(String s) {
        int[] counts = new int[128];
        for (char ch : s.toCharArray()) {
            counts[ch]++;
        }
        List<Character> blocks = new ArrayList<>();
        for (char ch = 0; ch < 128; ch++) {
            if (counts[ch] > 0) {
                blocks.add(ch);
            }
        }
        // Most copies first; each character is written out as one block.
        blocks.sort((a, b) -> counts[b] - counts[a]);
        StringBuilder out = new StringBuilder();
        for (char ch : blocks) {
            int copies = counts[ch];
            out.append(String.valueOf(ch).repeat(copies));
        }
        return out.toString();
    }
}
