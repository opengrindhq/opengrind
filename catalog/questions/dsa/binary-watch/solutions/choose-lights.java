class Solution {
    // The first four lights are the hour's, the other six the minute's.
    private static final int[] LIGHTS = {1, 2, 4, 8, 1, 2, 4, 8, 16, 32};
    private static final int HOUR_LIGHTS = 4;

    private List<String> answer;

    public List<String> readBinaryWatch(int turnedOn) {
        answer = new ArrayList<>();
        choose(0, turnedOn, 0, 0);
        return answer;
    }

    private void choose(int start, int left, int hour, int minute) {
        if (left == 0) {
            if (hour < 12 && minute < 60) {
                answer.add(String.format("%d:%02d", hour, minute));
            }
            return;
        }
        for (int i = start; i < LIGHTS.length; i++) {
            int value = LIGHTS[i];
            if (i < HOUR_LIGHTS) {
                choose(i + 1, left - 1, hour + value, minute);
            } else {
                choose(i + 1, left - 1, hour, minute + value);
            }
        }
    }
}
