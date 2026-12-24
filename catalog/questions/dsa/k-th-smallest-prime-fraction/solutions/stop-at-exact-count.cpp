#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> kthSmallestPrimeFraction(vector<int>& arr, int k) {
        double lo = 0.0, hi = 1.0;
        Scan s = {0, 0, 1};
        while (s.count != k) {
            double mid = (lo + hi) / 2;
            s = countAtMost(arr, mid);
            if (s.count > k) hi = mid;  // the answer is at most mid
            else if (s.count < k) lo = mid;  // the answer is above mid
        }
        // Exactly k fractions are at most mid, so the largest of them is number k.
        return {s.bestTop, s.bestBottom};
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
