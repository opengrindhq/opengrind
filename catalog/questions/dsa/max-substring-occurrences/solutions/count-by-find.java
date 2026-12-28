class Solution {
    public String maxOccurrences(String[] arr, String target) {
        String best = arr[0];
        int bestCount = -1;
        for (String s : arr) {
            int count = 0;
            int start = 0;
            int pos = s.indexOf(target, start);
            while (pos != -1) {
                count++;
                start = pos + 1;
                pos = s.indexOf(target, start);
            }
            if (count > bestCount) {
                best = s;
                bestCount = count;
            }
        }
        return best;
    }
}
