#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> kthSmallestPrimeFraction(vector<int>& arr, int k) {
        double lo = 0.0, hi = 1.0;
        for (int round = 0; round < 100; round++) {
            double mid = (lo + hi) / 2;
            if (countAtMost(arr, mid).count >= k) hi = mid;  // the answer is at most mid
            else lo = mid;                                   // the answer is above mid
        }
        Scan last = countAtMost(arr, hi);
        return {last.bestTop, last.bestBottom};
    }

private:
    // The fractions at most x: how many, and the largest of them. bestTop is 0 when there is none.
    struct Scan {
        long long count;
        int bestTop, bestBottom;
    };

    Scan countAtMost(vector<int>& arr, double x) {
        int n = arr.size();
        long long count = 0;
        int bestTop = 0, bestBottom = 1;
        int j = 1;  // never moves back: a bigger top needs a bigger bottom
        for (int i = 0; i < n - 1; i++) {
            j = max(j, i + 1);
            // A larger bottom makes the fraction smaller, so move j right until it is at most x.
            while (j < n && arr[i] > x * arr[j]) j++;
            count += n - j;
            if (j < n && (bestTop == 0 || (long long)arr[i] * bestBottom > (long long)bestTop * arr[j])) {
                bestTop = arr[i];
                bestBottom = arr[j];
            }
        }
        return {count, bestTop, bestBottom};
    }
};
