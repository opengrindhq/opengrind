class Solution {
    public int[] subarrayMedians(int[] arr, int[] starts, int[] ends) {
        int[] answers = new int[starts.length];
        for (int q = 0; q < starts.length; q++) {
            int start = starts[q], end = ends[q];
            int[] part = Arrays.copyOfRange(arr, start - 1, end);
            Arrays.sort(part);
            int k = (part.length + 1) / 2;
            int median = part[k - 1];
            answers[q] = median;
        }
        return answers;
    }
}
