class Solution {
    public List<String> chunkText(String text, int size, int overlap) {
        List<String> chunks = new ArrayList<>();
        if (text.isEmpty()) return chunks;
        int step = size - overlap;
        int start = 0;
        while (true) {
            int end = start + size;
            String chunk = text.substring(start, Math.min(end, text.length()));
            chunks.add(chunk);
            if (end >= text.length()) break; // every character is in a chunk now
            start += step;
        }
        return chunks;
    }
}
