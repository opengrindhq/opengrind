#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    int getMinSwaps(string num, int k) {
        string target = num;
        for (int step = 1; step <= k; step++) {
            nextArrangement(target);
        }
        string cur = num;
        int swaps = 0;
        int n = (int)cur.size();
        for (int place = 0; place < n; place++) {
            // The nearest copy of the digit the target needs at this place.
            int nearest = place;
            while (cur[nearest] != target[place]) nearest++;
            int moves = nearest - place;
            for (int p = nearest; p > place; p--) {
                swap(cur[p], cur[p - 1]);
            }
            swaps += moves;
        }
        return swaps;
    }

private:
    // Rewrite a in place as the next larger arrangement of its digits, as std::next_permutation does.
    void nextArrangement(string& a) {
        int last = (int)a.size() - 1;
        int i = last - 1;
        while (a[i] >= a[i + 1]) i--;
        int tail = i + 1;
        int j = last;
        while (a[j] <= a[i]) j--;
        swap(a[i], a[j]);
        for (int lo = tail, hi = last; lo < hi; lo++, hi--) {
            swap(a[lo], a[hi]);
        }
    }
};
