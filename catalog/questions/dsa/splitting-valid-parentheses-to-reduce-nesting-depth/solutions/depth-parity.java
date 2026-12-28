class Solution {
    public int[] maxDepthAfterSplit(String seq) {
        int depth = 0; // pairs open right now
        int[] answer = new int[seq.length()];
        for (int i = 0; i < seq.length(); i++) {
            char c = seq.charAt(i);
            int level;
            if (c == '(') {
                level = depth; // pairs already open around it
                depth++;
            } else {
                depth--;
                level = depth; // pairs still open around it
            }
            int group = level % 2;
            answer[i] = group;
        }
        return answer;
    }
}
