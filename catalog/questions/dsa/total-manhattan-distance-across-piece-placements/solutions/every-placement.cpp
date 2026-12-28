using namespace std;

class Solution {
public:
    int distanceSum(int m, int n, int k) {
        const long long mod = 1000000007LL;
        int cells = m * n;
        vector<int> chosen(k);
        for (int i = 0; i < k; i++) chosen[i] = i;
        long long total = 0;
        while (true) {
            // Cell number c is in row c / n and column c % n.
            long long added = 0;
            for (int i = 0; i < k; i++) {
                for (int j = i + 1; j < k; j++) {
                    int first = chosen[i], second = chosen[j];
                    int rowsApart = abs(first / n - second / n);
                    int columnsApart = abs(first % n - second % n);
                    added += rowsApart + columnsApart;
                }
            }
            total = (total + added) % mod;

            // Next placement: move the last piece that can still move, and pack the later ones behind it.
            int piece = k - 1;
            while (piece >= 0 && chosen[piece] == cells - k + piece) piece--;
            if (piece < 0) return (int)total;
            chosen[piece]++;
            for (int later = piece + 1; later < k; later++) chosen[later] = chosen[later - 1] + 1;
        }
    }
};
