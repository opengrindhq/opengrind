class Solution {
    public List<String> chunkText(String text, int size, int overlap) {
        List<String> chunks = new ArrayList<>();
        if (text.isEmpty()) return chunks;
        int step = size - overlap;
        int start = 0;
        while (true) {
            chunks.add(text.substring(start, Math.min(start + size, text.length())));
            if (start + size >= text.length()) break;
            start += step;
        }
        return chunks;
    }
}
