class Solution {
    private int[] balance; // employees arriving minus employees leaving, per building
    private int unbalanced; // how many buildings have a balance other than zero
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
            boolean even = unbalanced == 0; // one comparison instead of a look at every building
            if (even) {
                best = Math.max(best, granted);
            }
            return;
        }
        int origin = requests[index][0], target = requests[index][1];
        move(origin, -1); // grant the request
        move(target, 1);
        search(index + 1, granted + 1);
        move(target, -1); // undo it, then skip it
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
