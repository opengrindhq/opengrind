class Solution {
    public int[] shortestToChar(String s, char c) {
        int n = s.length();
        java.util.List<Integer> places = new java.util.ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == c) places.add(i);
        }
        int[] answer = new int[n];
        int[] gaps = new int[places.size()];
        for (int i = 0; i < n; i++) {
            int nearest = n;
            for (int k = 0; k < gaps.length; k++) {
                gaps[k] = Math.abs(i - places.get(k));
                nearest = Math.min(nearest, gaps[k]);
            }
            answer[i] = nearest;
        }
        return answer;
    }
}
