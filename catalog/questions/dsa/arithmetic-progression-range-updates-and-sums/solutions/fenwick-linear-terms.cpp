#include <vector>
using namespace std;

class ProgressionArray {
public:
    ProgressionArray(vector<int>& arr) {
        n = (int)arr.size();
        prefix.assign(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + arr[i];
        constantSum.assign(n + 2, 0);
        constantAway.assign(n + 2, 0);
        positionSum.assign(n + 2, 0);
        positionAway.assign(n + 2, 0);
    }

    void update(int l, int r, int val) {
        long long a = (long long)val - l;
        point(l, a, 1);
        point(r + 1, -a, -1);
    }

    long long rangeSum(int l, int r) {
        long long upToR = prefixTotal(r);
        long long beforeL = prefixTotal(l - 1);
        return upToR - beforeL;
    }

private:
    int n;
    vector<long long> prefix, constantSum, constantAway, positionSum, positionAway;

    // Each of the four is a Fenwick tree over the positions where changes were made.
    void add(vector<long long>& tree, int i, long long v) {
        for (; i < (int)tree.size(); i += i & -i) tree[i] += v;
    }

    long long query(const vector<long long>& tree, int i) const {
        long long s = 0;
        for (; i > 0; i -= i & -i) s += tree[i];
        return s;
    }

    void point(int j, long long da, long long db) {
        add(constantSum, j, da);
        add(constantAway, j, j * da);
        add(positionSum, j, db);
        add(positionAway, j, (long long)j * (j - 1) / 2 * db);
    }

    long long prefixTotal(int x) const {
        // Count every change from position 0, then take away the positions before it.
        long long cells = x + 1;
        long long t = (long long)x * (x + 1) / 2;
        long long cSum = query(constantSum, x);
        long long cAway = query(constantAway, x);
        long long pSum = query(positionSum, x);
        long long pAway = query(positionAway, x);
        long long constantPart = cells * cSum - cAway;
        long long positionPart = t * pSum - pAway;
        long long total = prefix[x] + constantPart + positionPart;
        return total;
    }
};
