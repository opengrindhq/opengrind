#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> regionAverages(vector<vector<int>>& image, int threshold) {
        int m = image.size(), n = image[0].size();
        // badH[r][c]: (r, c) and (r, c + 1) differ by more than the threshold.
        // badV[r][c]: (r, c) and (r + 1, c) differ by more than the threshold.
        vector<vector<int>> badH(m, vector<int>(n, 0)), badV(m, vector<int>(n, 0));
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (c + 1 < n && abs(image[r][c] - image[r][c + 1]) > threshold) badH[r][c] = 1;
                if (r + 1 < m && abs(image[r][c] - image[r + 1][c]) > threshold) badV[r][c] = 1;
            }
        }
        // colOk[i][j]: the horizontal pairs in column j, rows i..i+2, are all within the threshold.
        // rowOk[i][j]: the vertical pairs in row i, columns j..j+2, are all within the threshold.
        vector<vector<int>> colOk(m, vector<int>(n, 0)), rowOk(m, vector<int>(n, 0));
        for (int i = 0; i + 2 < m; i++) {
            for (int j = 0; j < n; j++) colOk[i][j] = !(badH[i][j] || badH[i + 1][j] || badH[i + 2][j]);
        }
        for (int i = 0; i < m; i++) {
            for (int j = 0; j + 2 < n; j++) rowOk[i][j] = !(badV[i][j] || badV[i][j + 1] || badV[i][j + 2]);
        }
        // Prefix sums of the image give any patch's total in constant time.
        vector<vector<long long>> pre(m + 1, vector<long long>(n + 1, 0));
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                pre[r + 1][c + 1] = pre[r][c + 1] + pre[r + 1][c] - pre[r][c] + image[r][c];
            }
        }
        // Difference arrays: adding a value to a whole 3 x 3 patch takes four corner updates.
        vector<vector<long long>> addSum(m + 1, vector<long long>(n + 1, 0)), addCnt(m + 1, vector<long long>(n + 1, 0));
        auto addPatch = [](vector<vector<long long>>& d, int i, int j, long long v) {
            d[i][j] += v;
            d[i][j + 3] -= v;
            d[i + 3][j] -= v;
            d[i + 3][j + 3] += v;
        };
        for (int i = 0; i + 2 < m; i++) {
            for (int j = 0; j + 2 < n; j++) {
                if (!(colOk[i][j] && colOk[i][j + 1] && rowOk[i][j] && rowOk[i + 1][j])) continue;
                long long total = pre[i + 3][j + 3] - pre[i][j + 3] - pre[i + 3][j] + pre[i][j];
                addPatch(addSum, i, j, total / 9);
                addPatch(addCnt, i, j, 1);
            }
        }
        // Two running sums turn the corner updates into the total and the count for each pixel.
        vector<vector<int>> result(m, vector<int>(n, 0));
        vector<long long> runSum(n, 0), runCnt(n, 0);
        for (int r = 0; r < m; r++) {
            long long rowSum = 0, rowCnt = 0;
            for (int c = 0; c < n; c++) {
                rowSum += addSum[r][c];
                rowCnt += addCnt[r][c];
                runSum[c] += rowSum;
                runCnt[c] += rowCnt;
                result[r][c] = runCnt[c] ? (int)(runSum[c] / runCnt[c]) : image[r][c];
            }
        }
        return result;
    }
};
