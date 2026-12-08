#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> kthSmallestPrimeFraction(vector<int>& arr, int k) {
        double lo = 0.0, hi = 1.0;
        for (int round = 0; round < 100; round++) {
            double mid = (lo + hi) / 2;
            if (scan(arr, mid).count >= k) hi = mid; else lo = mid;
        }
        Scan s = scan(arr, hi);
        return {s.bp, s.bq};
    }

private:
    // count: fractions at most x. bp == 0 means none was found.
    struct Scan {
        long long count;
        int bp, bq;
    };

    Scan scan(vector<int>& arr, double x) {
        int n = arr.size();
        long long count = 0;
        int bp = 0, bq = 1;
        int j = 1;
        for (int i = 0; i < n - 1; i++) {
            j = max(j, i + 1);
            // A larger denominator makes the fraction smaller, so move j right until it is at most x.
            while (j < n && arr[i] > x * arr[j]) j++;
            count += n - j;
            if (j < n && (bp == 0 || (long long)arr[i] * bq > (long long)bp * arr[j])) {
                bp = arr[i];
                bq = arr[j];
            }
        }
        return {count, bp, bq};
    }
};
