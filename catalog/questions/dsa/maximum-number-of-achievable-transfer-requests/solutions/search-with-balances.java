class Solution {
    private int[] balance;
    private int unbalanced;
    private int best;
    private int[][] requests;

    public int maximumRequests(int n, int[][] requests) {
        this.requests = requests;
        balance = new int[n];
        unbalanced = 0;
        best = 0;
        search(0, 0);
        return best;
    }

    private void search(int index, int granted) {
        if (index == requests.length) {
            if (unbalanced == 0) {
                best = Math.max(best, granted);
            }
            return;
        }
        int origin = requests[index][0], target = requests[index][1];
        move(origin, -1);
        move(target, 1);
        search(index + 1, granted + 1);
        move(target, -1);
        move(origin, 1);
        search(index + 1, granted);
    }

    private void move(int building, int step) {
        int before = balance[building], after = before + step;
        if (before == 0 && after != 0) {
            unbalanced++;
        } else if (before != 0 && after == 0) {
            unbalanced--;
        }
        balance[building] = after;
    }
}
