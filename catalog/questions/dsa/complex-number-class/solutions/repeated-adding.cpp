#include <cstdlib>
#include <string>
using namespace std;

class ComplexNumber {
    long long real, imag;
public:
    ComplexNumber(int real, int imag) : real(real), imag(imag) {}

    void plus(int real, int imag) {
        this->real += real;
        this->imag += imag;
    }

    void multiply(int real, int imag) {
        long long copyReal = real < 0 ? -this->real : this->real;
        long long copyImag = real < 0 ? -this->imag : this->imag;
        // The same number times i: the parts trade places, and the old imaginary part changes sign.
        long long turnReal = imag < 0 ? this->imag : -this->imag;
        long long turnImag = imag < 0 ? -this->real : this->real;
        long long sumReal = 0, sumImag = 0;
        int added = 0, turned = 0;
        while (added < abs(real)) {
            sumReal += copyReal;
            sumImag += copyImag;
            added++;
        }
        while (turned < abs(imag)) {
            sumReal += turnReal;
            sumImag += turnImag;
            turned++;
        }
        this->real = sumReal;
        this->imag = sumImag;
    }

    string print() { return to_string(real) + " + i" + to_string(imag); }
};
