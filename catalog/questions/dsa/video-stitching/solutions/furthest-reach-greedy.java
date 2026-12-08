class Solution {
    public int videoStitching(int[][] clips, int time) {
        // furthest[p] is the furthest end among clips that start at point p.
        int[] furthest = new int[time + 1];
        for (int[] clip : clips) {
            if (clip[0] <= time) {
                furthest[clip[0]] = Math.max(furthest[clip[0]], clip[1]);
            }
        }
        int count = 0, covered = 0, reach = 0;
        for (int point = 0; point < time; point++) {
            reach = Math.max(reach, furthest[point]);
            if (point == covered) {
                // The cover has run out here: take the furthest clip that reaches past this point.
                if (reach <= point) {
                    return -1;
                }
                count++;
                covered = reach;
                if (covered >= time) {
                    break;
                }
            }
        }
        return covered >= time ? count : -1;
    }
}
