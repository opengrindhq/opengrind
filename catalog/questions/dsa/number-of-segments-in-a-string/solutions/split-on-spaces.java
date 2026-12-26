class Solution {
    public int countSegments(String s) {
        String[] parts = s.split(" ", -1);
        int count = 0;
        for (String part : parts) {
            if (!part.isEmpty()) {  // spaces side by side or at an end leave empty parts
                count++;
            }
        }
        return count;
    }
}
