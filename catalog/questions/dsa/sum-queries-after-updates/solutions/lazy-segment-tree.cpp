#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> handleQuery(vector<int>& nums1, vector<int>& nums2, vector<vector<int>>& queries) {
        int n = nums1.size();
        ones.assign(4 * n, 0);
        flip.assign(4 * n, false);
        build(1, 0, n - 1, nums1);
        long long total = 0;
        for (int x : nums2) total += x;
        vector<long long> answers;
        for (auto& q : queries) {
            if (q[0] == 1) {
                update(1, 0, n - 1, q[1], q[2]);
            } else if (q[0] == 2) {
                long long growth = (long long)q[1] * ones[1];
                total += growth;
            } else {
                answers.push_back(total);
            }
        }
        return answers;
    }

private:
    // ones[node]: how many 1s the node's stretch holds. flip[node]: its children still owe it a flip.
    vector<int> ones;
    vector<bool> flip;

    void build(int node, int lo, int hi, const vector<int>& bits) {
        if (lo == hi) {
            ones[node] = bits[lo];
            return;
        }
        int mid = (lo + hi) / 2;
        build(2 * node, lo, mid, bits);
        build(2 * node + 1, mid + 1, hi, bits);
        ones[node] = ones[2 * node] + ones[2 * node + 1];
    }

    void flipNode(int node, int start, int end) {
        int size = end - start + 1;
        int held = ones[node];
        flip[node] = !flip[node];
        int now = size - held;
        ones[node] = now;
    }

    void update(int node, int lo, int hi, int left, int right) {
        if (right < lo || hi < left) return;
        if (left <= lo && hi <= right) {
            flipNode(node, lo, hi);
            return;
        }
        int mid = (lo + hi) / 2;
        if (flip[node]) {
            flipNode(2 * node, lo, mid);
            flipNode(2 * node + 1, mid + 1, hi);
            flip[node] = false;
        }
        update(2 * node, lo, mid, left, right);
        update(2 * node + 1, mid + 1, hi, left, right);
        int fromLeft = ones[2 * node];
        int fromRight = ones[2 * node + 1];
        int now = fromLeft + fromRight;
        ones[node] = now;
    }
};
