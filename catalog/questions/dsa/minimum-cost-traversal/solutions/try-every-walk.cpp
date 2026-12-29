#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    vector<int> a, b;
    int aToB = 0, bToA = 0, n = 0;
    string picks;      // the array picked at each index of the walk being tried
    vector<int> paid;  // that walk's total up to and including each index

    // The cheapest finished walk that begins with the picks made before index i.
    int walk(int i) {
        if (i == n) {
            int total = paid[n - 1];
            return total;
        }
        int before = i > 0 ? paid[i - 1] : 0;
        char last = i > 0 ? picks[i - 1] : ' ';

        picks[i] = 'a';
        paid[i] = before + a[i] + (last == 'b' ? bToA : 0);
        int withA = walk(i + 1);

        picks[i] = 'b';
        paid[i] = before + b[i] + (last == 'a' ? aToB : 0);
        int withB = walk(i + 1);
        return min(withA, withB);
    }

public:
    int minCostTraversal(vector<int>& a, vector<int>& b, int aToB, int bToA) {
        this->a = a;
        this->b = b;
        this->aToB = aToB;
        this->bToA = bToA;
        n = a.size();
        picks.assign(n, ' ');
        paid.assign(n, 0);
        int best = walk(0);
        return best;
    }
};
