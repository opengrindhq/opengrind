class Patient {
  constructor({ id = null, userId, fullName = null, email = null, dateOfBirth = null, phone = null, insurer = null,
    insuranceCoverPercent = 0 }) {
    // fullName and email are the user's, read with the patient. insurer is null for a patient who pays everything;
    // insuranceCoverPercent is the share of each invoice, after any discount, that the insurer pays: 0 to 100.
    Object.assign(this, { id, userId, fullName, email, dateOfBirth, phone, insurer, insuranceCoverPercent });
  }

  setInsurance(insurer, coverPercent) {
    this.insurer = insurer;
    this.insuranceCoverPercent = insurer == null ? 0 : coverPercent;
  }
}

module.exports = { Patient };
