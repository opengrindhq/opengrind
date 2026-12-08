#include <vector>
using namespace std;

class ProgressionArray {
public:
    ProgressionArray(vector<int>& arr) {
        n = (int)arr.size();
        prefix.assign(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + arr[i];
        sa.assign(n + 2, 0);
        sb.assign(n + 2, 0);
        sc.assign(n + 2, 0);
        sd.assign(n + 2, 0);
    }

    void update(int l, int r, int val) {
        long long a = (long long)val - l;
        point(l, a, 1);
        point(r + 1, -a, -1);
    }

    long long rangeSum(int l, int r) {
        return prefixTotal(r) - prefixTotal(l - 1);
    }

private:
    int n;
    vector<long long> prefix, sa, sb, sc, sd;

    void add(vector<long long>& tree, int i, long long v) {
        for (; i < (int)tree.size(); i += i & -i) tree[i] += v;
    }

    long long query(const vector<long long>& tree, int i) const {
        long long s = 0;
        for (; i > 0; i -= i & -i) s += tree[i];
        return s;
    }

    void point(int j, long long da, long long db) {
        add(sa, j, da);
        add(sb, j, j * da);
        add(sc, j, db);
        add(sd, j, (long long)j * (j - 1) / 2 * db);
    }

    long long prefixTotal(int x) const {
        long long t = (long long)x * (x + 1) / 2;
        return prefix[x] + (x + 1) * query(sa, x) - query(sb, x) + t * query(sc, x) - query(sd, x);
    }
};
