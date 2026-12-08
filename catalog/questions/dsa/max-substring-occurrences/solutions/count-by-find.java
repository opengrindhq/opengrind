class Solution {
    public String maxOccurrences(String[] arr, String target) {
        String best = arr[0];
        int bestCount = -1;
        for (String s : arr) {
            int count = 0;
            int pos = s.indexOf(target);
            while (pos != -1) {
                count++;
                pos = s.indexOf(target, pos + 1);
            }
            if (count > bestCount) {
                best = s;
                bestCount = count;
            }
        }
        return best;
    }
}
