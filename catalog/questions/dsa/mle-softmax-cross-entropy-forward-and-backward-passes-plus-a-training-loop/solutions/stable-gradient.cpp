#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    vector<double> trainSoftmax(vector<vector<double>>& features, vector<int>& labels, int classes, int steps, double rate) {
        int n = features.size();
        int d = features[0].size();
        vector<vector<double>> w(classes, vector<double>(d, 0.0));
        vector<double> losses;
        for (int s = 0; s < steps; s++) {
            vector<vector<double>> slopeSum = gradientSum(features, labels, w);
            for (int c = 0; c < classes; c++)
                for (int k = 0; k < d; k++)
                    w[c][k] -= rate * slopeSum[c][k] / n;
            losses.push_back(meanLoss(features, labels, w));
        }
        return losses;
    }

private:
    vector<double> scores(const vector<vector<double>>& w, const vector<double>& x) {
        vector<double> score(w.size(), 0.0);
        for (size_t c = 0; c < w.size(); c++)
            for (size_t k = 0; k < x.size(); k++) score[c] += w[c][k] * x[k];
        return score;
    }

    vector<vector<double>> gradientSum(const vector<vector<double>>& features, const vector<int>& labels, const vector<vector<double>>& w) {
        int classes = w.size();
        vector<vector<double>> grad(classes, vector<double>(w[0].size(), 0.0));
        for (size_t i = 0; i < features.size(); i++) {
            const vector<double>& x = features[i];
            vector<double> score = scores(w, x);
            double top = *max_element(score.begin(), score.end());
            vector<double> power(classes);
            double total = 0.0;
            for (int c = 0; c < classes; c++) {
                power[c] = exp(score[c] - top);
                total += power[c];
            }
            for (int c = 0; c < classes; c++) {
                double share = power[c] / total;
                double truth = c == labels[i] ? 1.0 : 0.0;
                double error = share - truth;
                for (size_t k = 0; k < x.size(); k++) grad[c][k] += error * x[k];
            }
        }
        return grad;
    }

    double meanLoss(const vector<vector<double>>& features, const vector<int>& labels, const vector<vector<double>>& w) {
        double lossSum = 0.0;
        for (size_t i = 0; i < features.size(); i++) {
            vector<double> score = scores(w, features[i]);
            double top = *max_element(score.begin(), score.end());
            double total = 0.0;
            for (double s : score) {
                double below = s - top;
                total += exp(below);  // the largest is e^0 = 1, so none overflows
            }
            double gap = top - score[labels[i]];  // how far the true class is under the largest score
            double rowLoss = gap + log(total);
            lossSum += rowLoss;
        }
        return lossSum / features.size();
    }
};
