#include <cmath>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<double> trainSoftmax(vector<vector<double>>& features, vector<int>& labels, int classes, int steps, double rate) {
        int n = features.size();
        int d = features[0].size();
        vector<vector<double>> w(classes, vector<double>(d, 0.0));
        vector<double> losses;
        for (int s = 0; s < steps; s++) {
            vector<vector<double>> grad(classes, vector<double>(d, 0.0));
            for (int i = 0; i < n; i++) {
                const vector<double>& x = features[i];
                vector<double> z = scores(w, x, classes, d);
                double m = *max_element(z.begin(), z.end());
                vector<double> e(classes);
                double total = 0.0;
                for (int c = 0; c < classes; c++) {
                    e[c] = exp(z[c] - m);
                    total += e[c];
                }
                for (int c = 0; c < classes; c++) {
                    double err = e[c] / total - (c == labels[i] ? 1.0 : 0.0);
                    for (int k = 0; k < d; k++) grad[c][k] += err * x[k];
                }
            }
            for (int c = 0; c < classes; c++)
                for (int k = 0; k < d; k++)
                    w[c][k] -= rate * grad[c][k] / n;
            double lossSum = 0.0;
            for (int i = 0; i < n; i++) {
                const vector<double>& x = features[i];
                vector<double> z = scores(w, x, classes, d);
                double m = *max_element(z.begin(), z.end());
                double total = 0.0;
                for (int c = 0; c < classes; c++) total += exp(z[c] - m);
                lossSum += m + log(total) - z[labels[i]];
            }
            losses.push_back(lossSum / n);
        }
        return losses;
    }

    vector<double> scores(const vector<vector<double>>& w, const vector<double>& x, int classes, int d) {
        vector<double> z(classes, 0.0);
        for (int c = 0; c < classes; c++)
            for (int k = 0; k < d; k++) z[c] += w[c][k] * x[k];
        return z;
    }
};
