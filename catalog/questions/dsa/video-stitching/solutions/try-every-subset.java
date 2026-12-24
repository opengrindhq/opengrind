import java.util.ArrayList;
import java.util.List;

class Solution {
    public int videoStitching(int[][] clips, int time) {
        // Try every set of clips, smallest sets first, and return the first size that covers the event.
        for (int size = 1; size <= clips.length; size++) {
            if (anySetCovers(clips, time, size, 0, new ArrayList<>())) {
                return size;
            }
        }
        return -1;
    }

    private boolean anySetCovers(int[][] clips, int time, int size, int next, List<int[]> chosen) {
        if (chosen.size() == size) {
            int reach = coveredTo(chosen);
            return reach >= time;
        }
        // Stop early enough to leave as many clips as the set still needs.
        int needed = size - chosen.size();
        for (int i = next; i + needed <= clips.length; i++) {
            chosen.add(clips[i]);
            if (anySetCovers(clips, time, size, i + 1, chosen)) {
                return true;
            }
            chosen.remove(chosen.size() - 1);
        }
        return false;
    }

    // How far these clips cover from 0 without a gap. Sorts a copy, so the set stays as it was.
    private int coveredTo(List<int[]> chosen) {
        List<int[]> ordered = new ArrayList<>(chosen);
        ordered.sort((a, b) -> a[0] - b[0]);
        int reach = 0;
        for (int[] clip : ordered) {
            if (clip[0] > reach) {
                break;
            }
            reach = Math.max(reach, clip[1]);
        }
        return reach;
    }
}
