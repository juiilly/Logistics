export interface TeamMember {
  id: number;
  name: string;
  emails: string[];
  contacts: string[];
  addresses: string[];
  createdAt: string;
  updatedAt?: string | null;
}

export interface TeamMemberRequest {
  name: string;
  emails: string[];
  contacts: string[];
  addresses: string[];
}

